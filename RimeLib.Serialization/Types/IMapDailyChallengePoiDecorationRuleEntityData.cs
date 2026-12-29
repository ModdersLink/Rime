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
	/// MapDailyChallengePoiDecorationRuleEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IMapDailyChallengePoiDecorationRuleEntityData :
		IEntityData,
		IMapPoiDecorationRuleEntityData
	{
		/// <remarks>
		/// Rule: 'DecoratorRuleAsset' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		new IDecoratorRuleAsset? Rule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuleActive: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		new bool RuleActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
