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
	/// MoveCycleParamData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IMoveCycleParamData :
		ILocomotionParamBlock
	{
		/// <remarks>
		/// LocoBinding: 'CreatureLocoBinding' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { TransitionSpeedMode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TriggerSpeedTransition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AccelDecelPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LocoTurnPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LocoEndPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LocoTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus.<br/>
		/// </remarks>
		ICreatureLocoBinding LocoBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocoContextDatabase: 'AntRef' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Incom, Walrus.<br/>
		/// </remarks>
		IAntRef LocoContextDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelContextDatabase: 'AntRef' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Incom, Walrus.<br/>
		/// </remarks>
		IAntRef AccelContextDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
