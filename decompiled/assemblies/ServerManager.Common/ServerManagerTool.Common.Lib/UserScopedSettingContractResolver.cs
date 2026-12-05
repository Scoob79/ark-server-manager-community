using System.Configuration;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace ServerManagerTool.Common.Lib;

public class UserScopedSettingContractResolver : DefaultContractResolver
{
	public static readonly UserScopedSettingContractResolver Instance = new UserScopedSettingContractResolver();

	protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
	{
		JsonProperty property = base.CreateProperty(member, memberSerialization);
		if ((member.CustomAttributes ?? new CustomAttributeData[0]).Any((CustomAttributeData a) => a.AttributeType == typeof(UserScopedSettingAttribute)))
		{
			property.ShouldSerialize = (object instance) => property.PropertyType.IsValueType || property.PropertyType == typeof(string);
		}
		else
		{
			property.ShouldSerialize = (object instance) => false;
		}
		return property;
	}
}
