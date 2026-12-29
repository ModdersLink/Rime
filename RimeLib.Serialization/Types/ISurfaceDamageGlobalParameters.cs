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
	/// SurfaceDamageGlobalParameters, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ISurfaceDamageGlobalParameters :
		IAsset
	{
		/// <remarks>
		/// HealthTransitions: 'SurfaceDamageHealthTransitionTemplate[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ISurfaceDamageHealthTransitionTemplate> HealthTransitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
