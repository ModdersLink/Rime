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
	/// ScenarioEntryStitchSlotAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
	/// </remarks>
	public interface IScenarioEntryStitchSlotAsset :
		IScenarioSchemaEnumDataEntryAsset
	{
		/// <summary>
		/// The type of ScenarioEntryStitchSlotAsset.StitchBlendAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBlendAsset?: 'BlendAsset' from Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25.<br/>
		/// Void: 'Void' from FC25.<br/>
		/// </remarks>
		public union StitchBlendAssetUnion(IBlendAsset?, Void);

		/// <remarks>
		/// StitchBlendAsset: 'BlendAsset' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, 'Void' in FC25.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		StitchBlendAssetUnion StitchBlendAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
