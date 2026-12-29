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
	/// PathLinkDataClass, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPathLinkDataClass :
		IDataContainer
	{
		/// <remarks>
		/// WaypointAnimationAntBinding: 'PamPathLinkBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { AntInPathLink: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TurnAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TurnPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PathLinkTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PathLinkIsMoving: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PathLinkType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WaypointFocalPoint: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WaypointFocalPointDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WaypointHeightOffset: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PathLinkDepth: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		IPamPathLinkBinding WaypointAnimationAntBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathLinkContextDatabase: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef PathLinkContextDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
