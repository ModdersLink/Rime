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
	/// FlagTrackerEntityData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IFlagTrackerEntityData :
		IEntityData
	{
		/// <remarks>
		/// AnimationBindings: 'FlagAnimationBinding' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { IsCrouched: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsMoving: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana.<br/>
		/// </remarks>
		IFlagAnimationBinding AnimationBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
