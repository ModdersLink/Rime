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
	/// ItemBlueprintRuntimeRef, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI.<br/>
	/// </remarks>
	public interface IItemBlueprintRuntimeRef
	{
		/// <remarks>
		/// DelayLoadBundleHash: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		uint DelayLoadBundleHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Material: 'MaterialDecl' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Packed: 0 } in DAI.<br/>
		/// </remarks>
		IMaterialDecl Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sound: 'SoundAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISoundAsset? Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyFallSound: 'SoundAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISoundAsset? BodyFallSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnDisplayTimelines: 'BWTimelineReference[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IBWTimelineReference> OnDisplayTimelines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
