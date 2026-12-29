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
	/// CustomizationSpawnData, declared in Pamplona, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface ICustomizationSpawnData :
		IExtraSpawnData
	{
		/// <remarks>
		/// VisualGroups: 'CustomizeVisual[]' in Pamplona, Tunguska.<br/>
		/// Flags: none in Pamplona, Tunguska.<br/>
		/// </remarks>
		IList<ICustomizeVisual> VisualGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
