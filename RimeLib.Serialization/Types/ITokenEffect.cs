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
	/// TokenEffect, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface ITokenEffect :
		ITokenStateItem_Client
	{
		/// <remarks>
		/// Effect: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? Effect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibleTo: 'TokenIconShowType' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		TokenIconShowType VisibleTo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
