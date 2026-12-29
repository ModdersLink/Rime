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
	/// BFUIInputActionListenerElementEntityData, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IBFUIInputActionListenerElementEntityData :
		IBFUIElementEntityData,
		IBFUILegacyElementEntityData
	{
		/// <summary>
		/// The type of BFUIInputActionListenerElementEntityData.InputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIInputAction: 'UIInputAction' from Casablanca.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Kingston.<br/>
		/// </remarks>
		public union InputActionUnion(UIInputAction, InputConceptIdentifier);

		/// <remarks>
		/// InputAction: 'UIInputAction' in Casablanca, 'InputConceptIdentifier' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0 in Casablanca, -1072663769 in Kingston.<br/>
		/// </remarks>
		InputActionUnion InputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsumeInput: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: true in Casablanca, Kingston.<br/>
		/// </remarks>
		bool ConsumeInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
