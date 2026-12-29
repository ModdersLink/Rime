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
	/// TweakableConfigAsset, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface ITweakableConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Variables: 'TweakableVarAsset[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<ITweakableVarAsset?> Variables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
