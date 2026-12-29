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
	/// EnumHubEntityData, declared in Casablanca, Excalibur, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Excalibur, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IEnumHubEntityData :
		IEnumLogicEntityBaseData
	{
		/// <remarks>
		/// InputCount: 'Int32' in Casablanca, Excalibur, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Kingston, Blittable in Glacier.<br/>
		/// Default: 2 in Casablanca, Excalibur, Glacier, Kingston.<br/>
		/// </remarks>
		int InputCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputSelect: 'Int32' in Casablanca, Excalibur, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Kingston, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Excalibur, Glacier, Kingston.<br/>
		/// </remarks>
		int InputSelect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HashedInput: 'UInt32[]' in Casablanca, Excalibur, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Excalibur, Glacier, Kingston.<br/>
		/// </remarks>
		IList<uint> HashedInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeName: 'CString' in Casablanca, Excalibur.<br/>
		/// Flags: LayoutImmutable in Casablanca, Excalibur.<br/>
		/// Default: "" in Casablanca, Excalibur.<br/>
		/// </remarks>
		string TypeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeRef: 'TypeInfoRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { TypeInfo: null, Asset: null } in Glacier, { Asset: null, TypeInfo: null } in Kingston.<br/>
		/// </remarks>
		ITypeInfoRef TypeRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
