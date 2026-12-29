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
	/// EulaWidgetData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IEulaWidgetData :
		IUIWidgetEntityData,
		IRimeWidgetEntityData
	{
		/// <summary>
		/// The type of EulaWidgetData.VerticalAlignment, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIElementAlignment: 'UIElementAlignment' from Genesis.<br/>
		/// RimeVerticalContentAlignment: 'RimeVerticalContentAlignment' from Roboto.<br/>
		/// </remarks>
		public union VerticalAlignmentUnion(UIElementAlignment, RimeVerticalContentAlignment);

		/// <summary>
		/// The type of EulaWidgetData.HorizontalAlignment, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIElementAlignment: 'UIElementAlignment' from Genesis.<br/>
		/// RimeHorizontalContentAlignment: 'RimeHorizontalContentAlignment' from Roboto.<br/>
		/// </remarks>
		public union HorizontalAlignmentUnion(UIElementAlignment, RimeHorizontalContentAlignment);

		/// <remarks>
		/// Eulas: 'EulaInfo[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IEulaInfo> Eulas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineBreakSpacing: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float LineBreakSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParagraphSpacing: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 30.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float ParagraphSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollStep: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 25.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float ScrollStep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalAlignment: 'UIElementAlignment' in Genesis, 'RimeVerticalContentAlignment' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 3 in Genesis, 0 in Roboto.<br/>
		/// </remarks>
		VerticalAlignmentUnion VerticalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalAlignment: 'UIElementAlignment' in Genesis, 'RimeHorizontalContentAlignment' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		HorizontalAlignmentUnion HorizontalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserAgreements: 'EulaInfo[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IEulaInfo> UserAgreements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
