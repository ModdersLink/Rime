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
	/// InputIconDataProviderEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IInputIconDataProviderEntityData :
		IInputIconOutputEntityData,
		IEntityData
	{
		/// <remarks>
		/// ActionMapId: 'CString' in Kingston.<br/>
		/// Flags: LayoutImmutable in Kingston.<br/>
		/// Default: "" in Kingston.<br/>
		/// </remarks>
		new string ActionMapId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Negation: 'InputIconNegationState' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		new InputIconNegationState Negation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Device: 'InputDeviceType' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 7 in Kingston.<br/>
		/// </remarks>
		new InputDeviceType Device
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputConcept: 'InputConceptIdentifier' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2009811455 in Kingston.<br/>
		/// </remarks>
		InputConceptIdentifier InputConcept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntryInput: 'EntryInputAction' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 899534898 in Kingston.<br/>
		/// </remarks>
		EntryInputAction EntryInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
