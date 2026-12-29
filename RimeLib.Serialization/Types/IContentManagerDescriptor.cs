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
	/// ContentManagerDescriptor, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IContentManagerDescriptor
	{
		/// <remarks>
		/// Content: 'ContentSet' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// Default: { SubLevelPresetRefs: null, SubLevelPresets: null, DSubLevelMaps: null, DSubLevels: null, DSubLevelRefs: null, DSubLevelMapRefs: null } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IContentSet Content
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContentLayer: 'ContentLayer' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		ContentLayer ContentLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameViewIndex: 'Int32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Blittable | Homogeneous in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		int GameViewIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamRealm: 'StreamRealm' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 1 in FC25, FC26, 2 in Madden25, Madden26.<br/>
		/// </remarks>
		StreamRealm StreamRealm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackingEnabled: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: true in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool TrackingEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsNetworkedResource: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable | Homogeneous in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IsNetworkedResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryLane: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool SecondaryLane
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
