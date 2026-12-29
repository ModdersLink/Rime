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
	/// DispatchersAsset, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IDispatchersAsset :
		IAsset
	{
		/// <remarks>
		/// Dispatchers: 'DispatcherBuildInstructions[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IDispatcherBuildInstructions?> Dispatchers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
