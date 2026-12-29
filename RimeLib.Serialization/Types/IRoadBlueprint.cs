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
	/// RoadBlueprint, declared in Genesis, Havana, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Havana, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface IRoadBlueprint :
		IObjectBlueprint
	{
		/// <remarks>
		/// Version: 'RoadBlueprintVersion' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Havana, Jupiter, none in NFS12.<br/>
		/// Default: 0 in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		RoadBlueprintVersion Version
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
		/// Locators: 'NFSRoadLocatorData[]' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<INFSRoadLocatorData?> Locators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsStreamed: 'Boolean' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: false in Genesis, Jupiter.<br/>
		/// </remarks>
		bool IsStreamed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
