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
	/// ProgressiveTaskData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, ValueType in DAI.<br/>
	/// </remarks>
	public interface IProgressiveTaskData :
		IJournalTaskData
	{
		/// <remarks>
		/// CurrentProgress: 'PlotFlagReference' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in Contact, DAI.<br/>
		/// </remarks>
		IPlotFlagReference CurrentProgress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Total: 'PlotFlagReference' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in Contact, DAI.<br/>
		/// </remarks>
		IPlotFlagReference Total
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuestTrackerDisplayType: 'QuestTrackerDisplayType' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		QuestTrackerDisplayType QuestTrackerDisplayType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContentType: 'JournalContentType' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		new JournalContentType ContentType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hash: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		new uint Hash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayConditions: 'PlotConditionReference[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		new IList<IPlotConditionReference> DisplayConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideConditions: 'PlotConditionReference[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		new IList<IPlotConditionReference> HideConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextReference: 'LocalizedStringReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { StringId: 0 } in DAI.<br/>
		/// </remarks>
		new ILocalizedStringReference TextReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuccessConditions: 'PlotConditionReference[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		new IList<IPlotConditionReference> SuccessConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompletionRewards: 'BaseRewardAsset[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		new IList<IBaseRewardAsset?> CompletionRewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FailureConditions: 'PlotConditionReference[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		new IList<IPlotConditionReference> FailureConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TexturePath: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		new string TexturePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
