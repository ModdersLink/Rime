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
	/// ConditionalLocalizedStringEntityData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IConditionalLocalizedStringEntityData :
		IConditionalStateEntityData
	{
		/// <remarks>
		/// ValueIfTrue: 'BWLocalizedStringReference' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { StringId: 0 } in Beyond.<br/>
		/// </remarks>
		IBWLocalizedStringReference ValueIfTrue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValueIfFalse: 'BWLocalizedStringReference' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { StringId: 0 } in Beyond.<br/>
		/// </remarks>
		IBWLocalizedStringReference ValueIfFalse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
