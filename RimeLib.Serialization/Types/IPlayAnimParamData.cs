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
	/// PlayAnimParamData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IPlayAnimParamData :
		ILocomotionParamBlock
	{
		/// <remarks>
		/// PlayAnimationBinding: 'CreaturePlayAnimationBinding' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { BranchInPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlignTranslation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlignFacingRotation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AntInPlayAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus.<br/>
		/// </remarks>
		ICreaturePlayAnimationBinding PlayAnimationBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
