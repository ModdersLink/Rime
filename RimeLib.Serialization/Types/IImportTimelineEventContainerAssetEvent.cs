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
	/// ImportTimelineEventContainerAssetEvent, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IImportTimelineEventContainerAssetEvent :
		IBWCSMAction
	{
		/// <remarks>
		/// AssetContainer: 'DataProviderParameterContainer' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ParameterValues: null, Asset: null } in Morrison.<br/>
		/// </remarks>
		IDataProviderParameterContainer AssetContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
