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
	/// WatergateInput, declared in Casablanca, Excalibur, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Casablanca, Excalibur, Incom, Tunguska, Walrus, Whiteshark, ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IWatergateInput
	{
		/// <remarks>
		/// InputType: 'WatergateInputType' in Casablanca, Excalibur, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Excalibur, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		WatergateInputType InputType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hash: 'UInt32' in Casablanca, Excalibur, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Excalibur, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint Hash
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
