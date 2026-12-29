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
	/// MetaMorphMultiStreamProvider, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IMetaMorphMultiStreamProvider :
		IMetaMorphMeshProvider
	{
		/// <remarks>
		/// ResultData: 'MetaMorphBlendData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IMetaMorphBlendData? ResultData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
