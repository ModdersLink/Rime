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
	/// FootballMetaMorphGraphDataMappingAsset, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballMetaMorphGraphDataMappingAsset :
		IAsset
	{
		/// <remarks>
		/// DataMapping: 'FootballMetaMorphGraphDataMapping[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IFootballMetaMorphGraphDataMapping> DataMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterVisualMapping: 'BlendMappingAsset' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IBlendMappingAsset? CharacterVisualMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
