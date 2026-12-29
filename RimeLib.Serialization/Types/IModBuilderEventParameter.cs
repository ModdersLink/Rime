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
	/// ModBuilderEventParameter, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IModBuilderEventParameter :
		IModBuilderPackedEnumValue,
		IModBuilderEnumValue
	{
		/// <remarks>
		/// ValueName: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "" in Glacier, Kingston.<br/>
		/// </remarks>
		string ValueName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterType: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt ParameterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideValueName: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool OverrideValueName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
