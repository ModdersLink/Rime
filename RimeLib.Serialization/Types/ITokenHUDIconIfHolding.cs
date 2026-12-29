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
	/// TokenHUDIconIfHolding, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface ITokenHUDIconIfHolding :
		ITokenStateItem_Client
	{
		/// <remarks>
		/// Icon: 'TokenIconInfo' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ITokenIconInfo Icon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldingTokenName: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string HoldingTokenName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
