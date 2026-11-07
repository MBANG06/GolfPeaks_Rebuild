using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;using System.Runtime.CompilerServices;using ES3Types;using UnityEngine;
namespace ES3Internal
{
	public static class ES3Reflection
	{
		public struct ES3ReflectedMember
		{
			private FieldInfo fieldInfo;

			private PropertyInfo propertyInfo;

			public bool isProperty;

			public bool IsNull 			{
				get
				{
					if (fieldInfo == null)
					{
						return propertyInfo == null;
					}
					return false;
				}
			}

			public string Name => null;

			public Type MemberType => null;

			public bool IsPublic 			=> false;
			public bool IsProtected 			=> false;
			public ES3ReflectedMember(object fieldPropertyInfo)
			{
				fieldInfo = null;
				propertyInfo = null;
				isProperty = false;
			}

			public void SetValue(object obj, object value)
			{
			}

			public object GetValue(object obj)
			{
				return null;
			}
		}

		public class ES3ReflectedMethod
		{
			private MethodInfo method;

			public ES3ReflectedMethod(Type type, string methodName, Type[] genericParameters, Type[] parameterTypes)
			{
				MethodInfo methodInfo = type.GetMethod(methodName, parameterTypes);
				MethodInfo methodInfo2 = methodInfo.MakeGenericMethod(genericParameters);
				method = methodInfo2;
			}

			public object Invoke(object obj, object[] parameters = null)
			{
				if ((object)method != null)
				{
					return method.Invoke(obj, parameters);
				}
				return new NullReferenceException();
			}
		}

		public const string memberFieldPrefix = "m_";

		public const string componentTagFieldName = "tag";

		public const string componentNameFieldName = "name";

		public static readonly Type serializableAttributeType;

		public static readonly Type serializeFieldAttributeType;

		public static readonly Type obsoleteAttributeType;

		public static readonly Type nonSerializedAttributeType;

		public static Type[] EmptyTypes;

		private static Assembly[] _assemblies;

		private static Assembly[] Assemblies => null;

		public static Type[] GetElementTypes(Type type)
		{
			return null;
		}

		public static List<FieldInfo> GetSerializableFields(Type type, bool safe = true, string[] memberNames = null)
		{
			return null;
		}

		public static List<PropertyInfo> GetSerializableProperties(Type type, bool safe = true, string[] memberNames = null)
		{
			return null;
		}

		public static bool TypeIsSerializable(Type type)
		{
			return false;
		}

		public static object CreateInstance(Type type)
		{
			return null;
		}

		public static object CreateInstance(Type type, params object[] args)
		{
			return null;
		}

		public static Array ArrayCreateInstance(Type type, int length)
		{
			return null;
		}

		public static Array ArrayCreateInstance(Type type, int[] dimensions)
		{
			return Array.CreateInstance(type, dimensions);
		}

		public static Type MakeGenericType(Type type, Type genericParam)
		{
			return null;
		}

		public static ES3ReflectedMember[] GetSerializableMembers(Type type, bool safe = true, string[] memberNames = null)
		{
			return null;
		}

		public static ES3ReflectedMember GetES3ReflectedProperty(Type type, string propertyName)
		{
			return default;
		}

		public static ES3ReflectedMember GetES3ReflectedMember(Type type, string fieldName)
		{
			return default;
		}

		public static IList<T> GetInstances<T>()
		{
			return null;
		}

		public static IList<Type> GetDerivedTypes(Type derivedType)
		{
			return null;
		}

		public static bool IsAssignableFrom(Type a, Type b)
		{
			return false;
		}

		public static Type GetGenericTypeDefinition(Type type)
		{
			return null;
		}

		public static Type[] GetGenericArguments(Type type)
		{
			return null;
		}

		public static int GetArrayRank(Type type)
		{
			return 0;
		}

		public static string GetAssemblyQualifiedName(Type type)
		{
			return null;
		}

		public static ES3ReflectedMethod GetMethod(Type type, string methodName, Type[] genericParameters, Type[] parameterTypes)
		{
			return null;
		}

		public static bool TypeIsArray(Type type)
		{
			return false;
		}

		public static Type GetElementType(Type type)
		{
			return null;
		}

		public static bool IsAbstract(Type type)
		{
			return false;
		}

		public static bool IsGenericType(Type type)
		{
			return false;
		}

		public static bool IsValueType(Type type)
		{
			return false;
		}

		public static bool IsEnum(Type type)
		{
			return false;
		}

		public static bool HasParameterlessConstructor(Type type)
		{
			return false;
		}

		public static ConstructorInfo GetParameterlessConstructor(Type type)
		{
			return null;
		}

		public static string GetShortAssemblyQualifiedName(Type type)
		{
			return null;
		}

		public static PropertyInfo GetProperty(Type type, string propertyName)
		{
			if ((object)type != null)
			{
				return type.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			return (PropertyInfo)(object)new NullReferenceException();
		}

		public static FieldInfo GetField(Type type, string fieldName)
		{
			return null;
		}

		public static bool IsPrimitive(Type type)
		{
			return false;
		}

		public static bool AttributeIsDefined(MemberInfo info, Type attributeType)
		{
			return Attribute.IsDefined(info, attributeType, inherit: true);
		}

		public static bool AttributeIsDefined(Type type, Type attributeType)
		{
			return false;
		}

		public static Type GetInterface(Type type, string interfaceName)
		{
			if ((object)type != null)
			{
				return type.GetInterface(interfaceName);
			}
			return (Type)(object)new NullReferenceException();
		}
	}
}
