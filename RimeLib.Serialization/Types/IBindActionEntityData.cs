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
	/// BindActionEntityData, declared in Beyond, Incom, Morrison, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IBindActionEntityData :
		IEntityData
	{
		/// <remarks>
		/// InvalidKeys: 'InputDeviceKeys[]' in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<InputDeviceKeys> InvalidKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeyBindingAction: 'KeyBindingAction' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IKeyBindingAction? KeyBindingAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemappingAnalogLevelThreshold: 'Float32' in Beyond, Incom, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison.<br/>
		/// Default: 0.5 in Beyond, Incom, Morrison.<br/>
		/// </remarks>
		float RemappingAnalogLevelThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConceptIndex: 'Int32' in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// Default: 0 in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// </remarks>
		int ConceptIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemappingMouseAxisLevelThreshold: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0.8 in Beyond, Morrison.<br/>
		/// </remarks>
		float RemappingMouseAxisLevelThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSigned: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool IsSigned
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsNegated: 'Boolean' in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// Default: false in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IsNegated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSecondary: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool IsSecondary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputMap: 'CString' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: "" in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		string InputMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListenToDeviceType: 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0 in Incom, Walrus.<br/>
		/// </remarks>
		int ListenToDeviceType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeviceTypeToClear: 'Int32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		int DeviceTypeToClear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkupImageStyle: 'Rime_TextureMarkupImageStyle' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		Rime_TextureMarkupImageStyle MarkupImageStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanRebindPad: 'Boolean' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: true in Walrus, Whiteshark.<br/>
		/// </remarks>
		bool CanRebindPad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Groups: 'BindActionGroup[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<IBindActionGroup> Groups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
