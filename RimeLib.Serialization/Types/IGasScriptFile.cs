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
	/// GasScriptFile, declared in FC25, FC26, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IGasScriptFile :
		IAsset
	{
		/// <remarks>
		/// GasScripts: 'GasScriptData[]' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IGasScriptData?> GasScripts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxScriptParameterCount: 'UInt32' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		uint MaxScriptParameterCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
