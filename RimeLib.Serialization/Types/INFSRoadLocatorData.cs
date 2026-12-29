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
	/// NFSRoadLocatorData, declared in Genesis, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, NFS12.<br/>
	/// Default of NFSModifierData.FrontStart: 0.0 in Genesis, Jupiter, NFS12.<br/>
	/// Default of NFSModifierData.FrontEnd: 0.0 in Genesis, Jupiter, NFS12.<br/>
	/// Default of NFSModifierData.BackStart: 0.0 in Genesis, Jupiter, NFS12.<br/>
	/// Default of NFSModifierData.BackEnd: 0.0 in Genesis, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface INFSRoadLocatorData :
		INFSModifierData
	{
		/// <remarks>
		/// Targets: 'GameObjectData[]' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<IGameObjectData?> Targets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoadData: 'NFSRoadData' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		INFSRoadData? RoadData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Direction: 'ERoadLocatorDirection' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, none in NFS12.<br/>
		/// Default: 0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		ERoadLocatorDirection Direction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
