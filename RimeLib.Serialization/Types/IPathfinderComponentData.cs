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
	/// PathfinderComponentData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IPathfinderComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// AvailableTuneLayers: 'PathfinderTuneLayer[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPathfinderTuneLayer?> AvailableTuneLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tune: 'PathfinderTune' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IPathfinderTune? Tune
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mode: 'PathfinderMode' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 2 in Morrison.<br/>
		/// </remarks>
		PathfinderMode Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
