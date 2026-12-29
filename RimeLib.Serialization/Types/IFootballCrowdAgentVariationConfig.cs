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
	/// FootballCrowdAgentVariationConfig, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballCrowdAgentVariationConfig :
		IAsset
	{
		/// <remarks>
		/// CrowdAgentPropConfig: 'FootballCrowdAgentVariationsConfigStruct[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IFootballCrowdAgentVariationsConfigStruct> CrowdAgentPropConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyApplyDesignColorForDefaultAgentType: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool OnlyApplyDesignColorForDefaultAgentType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
