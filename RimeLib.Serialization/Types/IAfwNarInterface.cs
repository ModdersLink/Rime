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
	/// AfwNarInterface, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IAfwNarInterface :
		IDataContainer
	{
		/// <remarks>
		/// Interface: 'AudioPatchInterfaceData' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAudioPatchInterfaceData? Interface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterfaceParameters: 'AfwNarInterfaceParameter[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IAfwNarInterfaceParameter?> InterfaceParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
