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
	/// AmmoData_InventoryTemplate, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IAmmoData_InventoryTemplate :
		IAmmoData_StandardTemplate
	{
		/// <remarks>
		/// AmmoDataID: 'ItemDataId' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { Id: 0 } in Beyond.<br/>
		/// </remarks>
		IItemDataId AmmoDataID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasAmmoDataID: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasAmmoDataID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
