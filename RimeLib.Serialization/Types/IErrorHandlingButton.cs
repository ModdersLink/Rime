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
	/// ErrorHandlingButton, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IErrorHandlingButton
	{
		/// <remarks>
		/// TextSid: 'LocalizedStringId' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ILocalizedStringId? TextSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionType: 'ErrorHandlingButtonActionType' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		ErrorHandlingButtonActionType ActionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideOnPlatforms: 'ErrorHandlingButtonPlatform[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<ErrorHandlingButtonPlatform> HideOnPlatforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
