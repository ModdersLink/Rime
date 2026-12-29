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
	/// StopAnimationDataClass, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IStopAnimationDataClass :
		IDataContainer
	{
		/// <remarks>
		/// WaypointAnimationAntBinding: 'PamStopWaypointAnimationBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { AntInStopWaypointAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StopAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WaypointAnimationPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StopWaypointAnimationTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WaypointAnimationType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		IPamStopWaypointAnimationBinding WaypointAnimationAntBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopAnimationContextDatabase: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef StopAnimationContextDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
