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
	/// PVZUIControllerStateEntityData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZUIControllerStateEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of PVZUIControllerStateEntityData.TargetPlayer, which differs between games.
		/// </summary>
		/// <remarks>
		/// LocalPlayerIndex: 'LocalPlayerIndex' from PVZGW1.<br/>
		/// LocalPlayerId: 'LocalPlayerId' from PVZGW2, PVZGW3.<br/>
		/// </remarks>
		public union TargetPlayerUnion(LocalPlayerIndex, LocalPlayerId);

		/// <remarks>
		/// TargetPlayer: 'LocalPlayerIndex' in PVZGW1, 'LocalPlayerId' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW1, PVZGW2, 255 in PVZGW3.<br/>
		/// </remarks>
		TargetPlayerUnion TargetPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// State: 'ControllerState' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IControllerState? State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsCancelable: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool IsCancelable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
