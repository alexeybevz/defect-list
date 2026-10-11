using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using DefectListDomain.Commands;
using DefectListDomain.Exceptions;
using DefectListDomain.Models;
using DefectListBusinessLogic.Services;
using ReporterBusinessLogic.Services.DbConnectionsFactory;

namespace DefectListBusinessLogic.Commands
{
    public class UpdateMeasurementMapDictionaryCommand : DbConnectionPmControlRepositoryBase, IUpdateMeasurementMapDictionaryCommand
    {
        public UpdateMeasurementMapDictionaryCommand(IDbConnectionFactory dbConnectionFactory)
            : base(dbConnectionFactory)
        {
        }

        public async Task ExecuteAsync(MeasurementMapDictionary dictionary, IReadOnlyList<RootItem> rootItems, string updatedBy)
        {
            MeasurementMapDictionarySketchFileValidator.EnsureFilesExist(dictionary.SketchFilePaths);

            const string updateSql = @"
                UPDATE MeasurementMapDictionary
                SET Name = @Name,
                    MeasurementsMapTypeFormId = @FormId,
                    Comment = @Comment,
                    RecordDate = GETDATE(),
                    UpdatedBy = @UpdatedBy
                WHERE Id = @Id AND IsActive = 1";

            const string deleteBindingsSql = @"
                DELETE FROM MeasurementMapDictionaryBinding
                WHERE MeasurementMapDictionaryId = @DictionaryId";

            const string insertBindingSql = @"
                INSERT INTO MeasurementMapDictionaryBinding
                    (MeasurementMapDictionaryId, RootItemId, Code_LSF82, CreateDate, CreatedBy)
                VALUES
                    (@DictionaryId, @RootItemId, @Code_LSF82, GETDATE(), @CreatedBy)";

            const string deleteSketchFilesSql = @"
                DELETE FROM MeasurementMapDictionarySketchFile
                WHERE MeasurementMapDictionaryId = @DictionaryId";

            const string insertSketchFileSql = @"
                INSERT INTO MeasurementMapDictionarySketchFile (MeasurementMapDictionaryId, SketchFilePath)
                VALUES (@DictionaryId, @SketchFilePath)";

            const string logSql = @"
                INSERT INTO MeasurementMapDictionaryLog
                    (MeasurementMapDictionaryId, Action, Name, Code_LSF82,
                     MeasurementsMapTypeFormId, Version, IsActive, Comment, BoundRootItems, CreateDate, CreatedBy)
                VALUES
                    (@Id, 3, @Name, @Code_LSF82, @FormId, @Version, 1, @Comment, @BoundRootItems, GETDATE(), @UpdatedBy)";

            using (var db = await CreateOpenConnectionAsync())
            using (var tran = db.BeginTransaction())
            {
                try
                {
                    var affectedRows = await db.ExecuteAsync(updateSql, new
                    {
                        dictionary.Id,
                        dictionary.Name,
                        FormId = dictionary.MeasurementsMapTypeFormId,
                        dictionary.Comment,
                        UpdatedBy = updatedBy
                    }, tran);

                    if (affectedRows == 0)
                        throw new KeyNotFoundException("Активный справочник не найден.");

                    await db.ExecuteAsync(deleteBindingsSql, new { DictionaryId = dictionary.Id }, tran);
                    foreach (var rootItem in rootItems)
                    {
                        await db.ExecuteAsync(insertBindingSql, new
                        {
                            DictionaryId = dictionary.Id,
                            RootItemId = rootItem.Id,
                            dictionary.Code_LSF82,
                            CreatedBy = updatedBy
                        }, tran);
                    }

                    await db.ExecuteAsync(deleteSketchFilesSql, new { DictionaryId = dictionary.Id }, tran);
                    foreach (var sketchFilePath in dictionary.SketchFilePaths ?? new List<string>())
                    {
                        await db.ExecuteAsync(insertSketchFileSql, new
                        {
                            DictionaryId = dictionary.Id,
                            SketchFilePath = sketchFilePath
                        }, tran);
                    }

                    await db.ExecuteAsync(logSql, new
                    {
                        dictionary.Id,
                        dictionary.Name,
                        dictionary.Code_LSF82,
                        FormId = dictionary.MeasurementsMapTypeFormId,
                        dictionary.Version,
                        dictionary.Comment,
                        BoundRootItems = string.Join("; ", rootItems.Select(x => x.Izdel).ToList()),
                        UpdatedBy = updatedBy
                    }, tran);

                    tran.Commit();
                }
                catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                {
                    tran.Rollback();
                    throw new MeasurementMapDictionaryBindingConflictException(
                        "Для одного или нескольких выбранных изделий уже существует " +
                        $"справочник карты измерений на номенклатуру с кодом {dictionary.Code_LSF82}. " +
                        "Выберите другие изделия.");
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
    }
}