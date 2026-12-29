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
	/// UIElementDataList, declared in Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IUIElementDataList :
		IDataContainer,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// List: 'UIElementData[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IUIElementData?> List
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ElementData: 'UIElementData[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IUIElementData?> ElementData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
