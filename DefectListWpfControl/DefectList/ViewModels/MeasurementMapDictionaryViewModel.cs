using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using DefectListDomain.Models;
using DefectListWpfControl.ViewModelImplement;

namespace DefectListWpfControl.DefectList.ViewModels
{
    public class MeasurementMapDictionaryViewModel : ViewModel
    {
        private static readonly PropertyInfo[] SearchableProperties = typeof(MeasurementMapDictionaryViewModel)
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.CanRead && IsSearchableType(property.PropertyType))
            .ToArray();

        private readonly MeasurementMapDictionary _model;

        public int Id => _model.Id;
        public string Name => _model.Name;
        public int Code_LSF82 => _model.Code_LSF82;
        public int MeasurementsMapTypeFormId => _model.MeasurementsMapTypeFormId;
        public string MeasurementsMapTypeFormName => _model.MeasurementsMapTypeFormName;
        public int Version => _model.Version;
        public bool IsActive => _model.IsActive;
        public string Comment => _model.Comment;
        public DateTime CreateDate => _model.CreateDate;
        public string CreatedBy => _model.CreatedBy;
        public DateTime RecordDate => _model.RecordDate;
        public string UpdatedBy => _model.UpdatedBy;
        public IEnumerable<MeasurementMapDictionaryItem> Items => _model.Items;
        public string BoundRootItemNames => _model.BoundRootItemNames;

        private string _detal;
        public string Detal
        {
            get { return _detal; }
            set { _detal = value; NotifyPropertyChanged(nameof(Detal)); }
        }

        public MeasurementMapDictionaryViewModel(MeasurementMapDictionary model)
        {
            _model = model;
        }

        public bool MatchesFilter(string propertyName, string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return true;

            var property = SearchableProperties.FirstOrDefault(item => item.Name == propertyName);
            if (property == null)
                return true;

            var value = FormatSearchValue(property.GetValue(this, null));
            return value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsSearchableType(Type propertyType)
        {
            var type = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
            return type == typeof(string)
                   || type.IsPrimitive
                   || type.IsEnum
                   || type == typeof(decimal)
                   || type == typeof(DateTime)
                   || type == typeof(DateTimeOffset)
                   || type == typeof(Guid);
        }

        private static string FormatSearchValue(object value)
        {
            if (value == null) return string.Empty;
            if (value is bool)
                return (bool)value ? "Да true" : "Нет false";
            if (value is DateTime)
                return ((DateTime)value).ToString("dd.MM.yyyy", CultureInfo.CurrentCulture);

            return Convert.ToString(value, CultureInfo.CurrentCulture);
        }
    }
}