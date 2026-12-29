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
	/// GearBagSpec, declared in NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12, Venice.<br/>
	/// </remarks>
	public interface IGearBagSpec :
		IAsset
	{
		/// <remarks>
		/// MaxPrimaryWeapons: 'UInt32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 3 in NFS12, Venice.<br/>
		/// </remarks>
		uint MaxPrimaryWeapons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSecondaryWeapons: 'UInt32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 2 in NFS12, Venice.<br/>
		/// </remarks>
		uint MaxSecondaryWeapons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSidearms: 'UInt32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 2 in NFS12, Venice.<br/>
		/// </remarks>
		uint MaxSidearms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxGadgetsPerSlot: 'UInt32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 2 in NFS12, Venice.<br/>
		/// </remarks>
		uint MaxGadgetsPerSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GadgetSlots: 'UInt32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 4 in NFS12, Venice.<br/>
		/// </remarks>
		uint GadgetSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildSpecs: 'GearBagSpec[]' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// </remarks>
		IList<IGearBagSpec?> ChildSpecs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
