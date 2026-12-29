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
	/// UIButtonLegendActionMappings, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IUIButtonLegendActionMappings :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Mappings: 'UIButtonLegendActionMapping[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<IUIButtonLegendActionMapping> Mappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
