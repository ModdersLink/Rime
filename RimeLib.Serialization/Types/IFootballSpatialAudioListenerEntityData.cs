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
	/// FootballSpatialAudioListenerEntityData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballSpatialAudioListenerEntityData :
		ISpatialAudioListenerEntityData
	{
		/// <remarks>
		/// ExcludedListeners: 'LocalPlayerId[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<LocalPlayerId> ExcludedListeners
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultRadius: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 10.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float DefaultRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Perimeter: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1000.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float Perimeter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRelevance: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.2 in Madden25, Madden26.<br/>
		/// </remarks>
		float MinRelevance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Falloff: 'FadeCurveType' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 2 in Madden25, Madden26.<br/>
		/// </remarks>
		FadeCurveType Falloff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveExcludedListeners: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26.<br/>
		/// </remarks>
		bool RemoveExcludedListeners
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
