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
	/// UIBlueprintSelector, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IUIBlueprintSelector :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// UIBlueprints: 'UIBlueprintChoice[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IUIBlueprintChoice> UIBlueprints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
