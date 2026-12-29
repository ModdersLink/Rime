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
	/// FranchiseLoadingScreenData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFranchiseLoadingScreenData :
		IDataContainer
	{
		/// <remarks>
		/// HomePortraitModule: 'PortraitData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { FirstName: "", LastName: "", StatText: "", PortraitImageId: 0, TeamColorG: 0.0, PortraitLibraryId: 0, TeamColorR: 0.0, TeamColorB: 0.0, TeamColorHex: 0, LogoImageId: 0, LogoLibraryId: 0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IPortraitData HomePortraitModule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoachPortraitModule: 'PortraitData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { FirstName: "", LastName: "", StatText: "", PortraitImageId: 0, TeamColorG: 0.0, PortraitLibraryId: 0, TeamColorR: 0.0, TeamColorB: 0.0, TeamColorHex: 0, LogoImageId: 0, LogoLibraryId: 0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IPortraitData CoachPortraitModule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GoalModule: 'GoalsData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { Value2: "", Title: "", Value1: "", Goal2: "", Goal0: "", Goal1: "", Value0: "" } in Madden25, Madden26.<br/>
		/// </remarks>
		IGoalsData GoalModule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwayPortraitModule: 'PortraitData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { FirstName: "", LastName: "", StatText: "", PortraitImageId: 0, TeamColorG: 0.0, PortraitLibraryId: 0, TeamColorR: 0.0, TeamColorB: 0.0, TeamColorHex: 0, LogoImageId: 0, LogoLibraryId: 0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IPortraitData AwayPortraitModule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffenseGameplan: 'GameplanData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { Title: "", Description: "", LibraryId: 0, ImageId: 0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IGameplanData OffenseGameplan
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefenseGameplan: 'GameplanData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { Title: "", Description: "", LibraryId: 0, ImageId: 0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IGameplanData DefenseGameplan
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HomeTeamInfo: 'TeamInfoData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { Location: "", LogoLibraryId: 0, LogoImageId: 0 } in Madden25, Madden26.<br/>
		/// </remarks>
		ITeamInfoData HomeTeamInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwayTeamInfo: 'TeamInfoData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { Location: "", LogoLibraryId: 0, LogoImageId: 0 } in Madden25, Madden26.<br/>
		/// </remarks>
		ITeamInfoData AwayTeamInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComparisonModule: 'ComparisonData[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IComparisonData> ComparisonModule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompareTitle: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string CompareTitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsShowingGameplan: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IsShowingGameplan
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldAllowGamePlan: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool ShouldAllowGamePlan
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
