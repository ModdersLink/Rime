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
	/// RelativeIkFeatureAsset, declared in FC25, FC26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Morrison.<br/>
	/// </remarks>
	public interface IRelativeIkFeatureAsset :
		IRigFeatureAsset
	{
		/// <remarks>
		/// RelativeIkRegions: 'RelativeIkRegionAsset[]' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IList<IRelativeIkRegionAsset?> RelativeIkRegions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VirtualJoints: 'RelativeIkVirtualJoint[]' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IList<IRelativeIkVirtualJoint?> VirtualJoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelativeIkPairingQueuePointer: 'PointerAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IPointerAsset? RelativeIkPairingQueuePointer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelativeIkTagPairingQueuePointer: 'PointerAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IPointerAsset? RelativeIkTagPairingQueuePointer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightDeterminingJoint: 'Int32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		int HeightDeterminingJoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
