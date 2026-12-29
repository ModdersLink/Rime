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
	/// UIGamemodeTextTwoLineEvent, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IUIGamemodeTextTwoLineEvent :
		IUIGameEvent
	{
		/// <summary>
		/// The type of UIGamemodeTextTwoLineEvent.UpperLine, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedString?: 'LocalizedString' from Incom, Walrus.<br/>
		/// string: 'CString' from Whiteshark.<br/>
		/// </remarks>
		public union UpperLineUnion(ILocalizedString?, string);

		/// <summary>
		/// The type of UIGamemodeTextTwoLineEvent.LowerLine, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedString?: 'LocalizedString' from Incom, Walrus.<br/>
		/// string: 'CString' from Whiteshark.<br/>
		/// </remarks>
		public union LowerLineUnion(ILocalizedString?, string);

		/// <remarks>
		/// UpperLine: 'LocalizedString' in Incom, Walrus, 'CString' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		UpperLineUnion UpperLine
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowerLine: 'LocalizedString' in Incom, Walrus, 'CString' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		LowerLineUnion LowerLine
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
