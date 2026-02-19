using System.ComponentModel;
using System.Reflection;
using IAM.Domain.Attributes;

namespace IAM.Domain.Extensions
{
    public static class EnumExtensions
    {
        public static string GetDescription(this Enum value)
        {
            try
            {
                var field = value.GetEnumFieldInfo();
                return GetFieldDescription(field);
            }
            catch (Exception)
            {
                return string.Format("Error: Value {0} is undefined.", (int)(dynamic)value);
            }
        }

        public static bool HasIgnoreForSelectListAttribute(this Enum value)
        {
            try
            {
                var field = value.GetEnumFieldInfo();
                return FieldHasIgnoreForSelectListAttribute(field);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static FieldInfo GetEnumFieldInfo(this Enum value)
        {
            Type type = value.GetType();

            var name = Enum.GetName(type, value);
            var field = type.GetField(name);

            return field;
        }

        private static string GetFieldDescription(FieldInfo field)
        {
            var attr = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;

            if (ReferenceEquals(null, attr))
            {
                return field.Name;
            }

            return attr.Description;
        }

        private static bool FieldHasIgnoreForSelectListAttribute(FieldInfo field)
        {
            var attr = Attribute.GetCustomAttribute(field, typeof(IgnoreForSelectListAttribute)) as IgnoreForSelectListAttribute;

            return attr != null;
        }
    }
}
