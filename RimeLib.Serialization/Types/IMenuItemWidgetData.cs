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
	/// MenuItemWidgetData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IMenuItemWidgetData :
		IRimeWidgetEntityData,
		IUIWidgetEntityData
	{
		/// <remarks>
		/// WidgetSize: 'Vec2' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IVec2 WidgetSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSelected: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: true in Excalibur, Roboto.<br/>
		/// </remarks>
		bool IsSelected
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Active: 'Boolean' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: true in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		bool Active
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputActions: 'MenuInputActionMapping[]' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IList<IMenuInputActionMapping> InputActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepeatInputTime: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0.1 in Roboto.<br/>
		/// </remarks>
		float RepeatInputTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepeatInputDelay: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0.5 in Roboto.<br/>
		/// </remarks>
		float RepeatInputDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
