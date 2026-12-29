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
	/// AntRefBoolAssignment, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Contact, ValueType in Morrison.<br/>
	/// </remarks>
	public interface IAntRefBoolAssignment
	{
		/// <remarks>
		/// AntBool: 'AntRef' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, none in Morrison.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef AntBool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: true in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
