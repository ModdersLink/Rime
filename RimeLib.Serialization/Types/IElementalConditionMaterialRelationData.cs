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
	/// ElementalConditionMaterialRelationData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IElementalConditionMaterialRelationData :
		IPhysicsMaterialRelationPropertyData
	{
		/// <remarks>
		/// ElementalConditionData: 'ElementalConditionData[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IElementalConditionData?> ElementalConditionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
