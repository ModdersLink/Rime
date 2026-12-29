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
	/// BehaviorInjectionEntityData, declared in FC25, FC26, Glacier, Kingston, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IBehaviorInjectionEntityData :
		IEntityData,
		IBehaviorTreeBaseEntityData
	{
		/// <remarks>
		/// NodeName: 'CString' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Kingston, Madden25, none in FC26, Glacier, Madden26.<br/>
		/// Default: "" in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		string NodeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InjectableNode: 'CString' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Kingston, Madden25, none in FC26, Glacier, Madden26.<br/>
		/// Default: "" in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		string InjectableNode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BehaviorTree: 'BehaviorTreeData' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		IBehaviorTreeData? BehaviorTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Kingston, Madden25, Madden26, 1 in Glacier.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InjectionOptions: 'EInjectionOptions' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		EInjectionOptions InjectionOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TreeTemplate: 'TemplateAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ITemplateAsset? TreeTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
