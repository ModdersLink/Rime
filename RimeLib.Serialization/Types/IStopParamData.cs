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
	/// StopParamData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IStopParamData :
		ILocomotionParamBlock
	{
		/// <remarks>
		/// StopBinding: 'CreatureStopBinding' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { StopAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StopRelativeFacingAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StopPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StopTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus.<br/>
		/// </remarks>
		ICreatureStopBinding StopBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopContextDatabase: 'AntRef' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Incom, Walrus.<br/>
		/// </remarks>
		IAntRef StopContextDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
