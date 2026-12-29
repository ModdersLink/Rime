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
	/// AIStateEntityData, declared in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAIStateEntityData :
		IEntityData
	{
		/// <remarks>
		/// Binding: 'AIStateBinding' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AwarenessState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlertTransitionVariation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SuspicionLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca.<br/>
		/// </remarks>
		IAIStateBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyInitialVORadius: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 30.0 in Casablanca.<br/>
		/// </remarks>
		float FriendlyInitialVORadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyInitialVORadius: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 30.0 in Casablanca.<br/>
		/// </remarks>
		float EnemyInitialVORadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
