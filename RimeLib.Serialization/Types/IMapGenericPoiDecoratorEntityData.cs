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
	/// MapGenericPoiDecoratorEntityData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IMapGenericPoiDecoratorEntityData :
		IEntityData
	{
		/// <remarks>
		/// RuleSets: 'DecoratorRuleSet[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IDecoratorRuleSet> RuleSets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
