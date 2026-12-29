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
	/// ReactionAssetsInterface, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IReactionAssetsInterface :
		IAntAsset
	{
		/// <summary>
		/// The type of ReactionAssetsInterface.ReactionsStandingCelebrationCycles, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union ReactionsStandingCelebrationCyclesUnion(Void, IAssetListAsset?);

		/// <remarks>
		/// CycleInjurySitting: 'SequenceContainerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ISequenceContainerAsset? CycleInjurySitting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MedInjurySitDown: 'SequenceContainerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ISequenceContainerAsset? MedInjurySitDown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MedInjuryGetupFromSitting: 'SequenceContainerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ISequenceContainerAsset? MedInjuryGetupFromSitting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleInjurySittingMotionForSub: 'SequenceContainerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ISequenceContainerAsset? CycleInjurySittingMotionForSub
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionsStandingCelebrationCycles: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ReactionsStandingCelebrationCyclesUnion ReactionsStandingCelebrationCycles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
