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
	/// MenuWidgetData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IMenuWidgetData :
		IRimeWidgetEntityData,
		IUIWidgetEntityData
	{
		/// <summary>
		/// The type of MenuWidgetData.NavigateLeftActions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;UIInputAction&gt;: 'UIInputAction[]' from Genesis.<br/>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from Roboto.<br/>
		/// </remarks>
		public union NavigateLeftActionsUnion(IList<UIInputAction>, IList<EntryInputAction>);

		/// <summary>
		/// The type of MenuWidgetData.NavigateRightActions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;UIInputAction&gt;: 'UIInputAction[]' from Genesis.<br/>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from Roboto.<br/>
		/// </remarks>
		public union NavigateRightActionsUnion(IList<UIInputAction>, IList<EntryInputAction>);

		/// <summary>
		/// The type of MenuWidgetData.NavigateUpActions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;UIInputAction&gt;: 'UIInputAction[]' from Genesis.<br/>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from Roboto.<br/>
		/// </remarks>
		public union NavigateUpActionsUnion(IList<UIInputAction>, IList<EntryInputAction>);

		/// <summary>
		/// The type of MenuWidgetData.NavigateDownActions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;UIInputAction&gt;: 'UIInputAction[]' from Genesis.<br/>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from Roboto.<br/>
		/// </remarks>
		public union NavigateDownActionsUnion(IList<UIInputAction>, IList<EntryInputAction>);

		/// <remarks>
		/// InitialFocusItemIndex: 'Int32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		int InitialFocusItemIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigateLeftActions: 'UIInputAction[]' in Genesis, 'EntryInputAction[]' in Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		NavigateLeftActionsUnion NavigateLeftActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigateRightActions: 'UIInputAction[]' in Genesis, 'EntryInputAction[]' in Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		NavigateRightActionsUnion NavigateRightActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigateUpActions: 'UIInputAction[]' in Genesis, 'EntryInputAction[]' in Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		NavigateUpActionsUnion NavigateUpActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigateDownActions: 'UIInputAction[]' in Genesis, 'EntryInputAction[]' in Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		NavigateDownActionsUnion NavigateDownActions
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
		/// AllowAutomaticNavigationLinks: 'Boolean' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: false in Genesis, Roboto.<br/>
		/// </remarks>
		bool AllowAutomaticNavigationLinks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOverlayMenu: 'Boolean' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: false in Genesis, Roboto.<br/>
		/// </remarks>
		bool IsOverlayMenu
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AcceptInputByDefault: 'Boolean' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: true in Genesis, Roboto.<br/>
		/// </remarks>
		bool AcceptInputByDefault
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
	}
}
