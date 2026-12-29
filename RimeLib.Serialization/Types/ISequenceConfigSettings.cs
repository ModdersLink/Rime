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
	/// SequenceConfigSettings, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISequenceConfigSettings :
		ISequenceConfigBase
	{
		/// <summary>
		/// The type of SequenceConfigSettings.Asset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFootballRenderSettingsAsset?: 'FootballRenderSettingsAsset' from Madden25.<br/>
		/// IRenderSettingsAsset?: 'RenderSettingsAsset' from Madden26.<br/>
		/// </remarks>
		public union AssetUnion(IFootballRenderSettingsAsset?, IRenderSettingsAsset?);

		/// <remarks>
		/// Asset: 'FootballRenderSettingsAsset' in Madden25, 'RenderSettingsAsset' in Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		AssetUnion Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
