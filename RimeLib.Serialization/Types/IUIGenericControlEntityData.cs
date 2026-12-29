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
	/// UIGenericControlEntityData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IUIGenericControlEntityData :
		IUIControlBaseData
	{
		/// <remarks>
		/// PropertiesData: 'UIControlProperty[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IUIControlProperty> PropertiesData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
