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
	/// ObjectDataEntityData, declared in Casablanca, Excalibur, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Excalibur, Glacier, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IObjectDataEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Excalibur, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Excalibur, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Data: 'DataContainer' in Casablanca, Excalibur, Glacier, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Excalibur, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		IDataContainer? Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeName: 'CString' in Casablanca, Excalibur, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Excalibur, Tunguska.<br/>
		/// Default: "" in Casablanca, Excalibur, Tunguska.<br/>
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
