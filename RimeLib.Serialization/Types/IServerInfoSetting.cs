///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// ServerInfoSetting, declared in DAI, Havana, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IServerInfoSetting
	{
		/// <remarks>
		/// Key: 'CString' in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Default: "" in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		string Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Default: "" in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBool: 'Boolean' in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Default: false in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		bool IsBool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumValues: 'ServerInfoEnumValue[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IServerInfoEnumValue> EnumValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEnum: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool IsEnum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
